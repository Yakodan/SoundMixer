namespace SoundMixer.Core.DSP;

/// <summary>
/// Процессор голосовых эффектов. Применяется ПОСЛЕ компрессора в DSP-цепочке.
/// Эффекты: 0=Выкл, 1=Писклявый, 2=Бас, 3=Робот, 4=Эхо, 5=Космос(реверб), 6=Телефон,
/// 7=Тремоло, 8=Под водой, 9=Мегафон, 10=Вибрато, 11=Демон
/// </summary>
public class VoiceEffectProcessor : IDSPProcessor
{
    public string Name => "Voice Effect";
    public bool IsEnabled { get; set; } = false;
    public int Order { get; set; } = 5;

    public int EffectType { get; set; } = 0;
    public float Amount { get; set; } = 0.5f;

    // === Pitch shift (Doppler / delay-line) ===
    private readonly float[] _pitchBuf = new float[8192];
    private int _pitchWritePos = 0;
    private float _delayPhase = 0;

    // === Echo ===
    private readonly float[] _echoBuf = new float[48000];
    private int _echoWritePos = 0;

    // === Robot (ring modulation) ===
    private double _robotPhase = 0;

    // === Reverb (Schroeder: 4 comb + 2 allpass) ===
    private readonly float[] _comb1 = new float[1687];
    private readonly float[] _comb2 = new float[1601];
    private readonly float[] _comb3 = new float[2053];
    private readonly float[] _comb4 = new float[2251];
    private int _c1, _c2, _c3, _c4;
    private readonly float[] _ap1 = new float[347];
    private readonly float[] _ap2 = new float[113];
    private int _a1, _a2;

    // === Telephone (bandpass via BiQuad) ===
    private BiQuadFilter? _telHp;
    private BiQuadFilter? _telLp;
    private int _telSr;

    // === Tremolo (амплитудная модуляция LFO) ===
    private double _tremoloPhase = 0;

    // === Underwater (lowpass с модуляцией частоты) ===
    private BiQuadFilter? _underLp;
    private double _underPhase = 0;
    private int _underSr;

    // === Megaphone (bandpass + distortion) ===
    private BiQuadFilter? _megaHp;
    private BiQuadFilter? _megaLp;
    private int _megaSr;

    public void Process(float[] buffer, int offset, int count, int sampleRate, int channels)
    {
        if (!IsEnabled || EffectType == 0) return;

        switch (EffectType)
        {
            case 1: ProcessPitch(buffer, offset, count, 1.25f + Amount * 0.75f); break;
            case 2: ProcessPitch(buffer, offset, count, 0.85f - Amount * 0.35f); break;
            case 3: ProcessRobot(buffer, offset, count, sampleRate); break;
            case 4: ProcessEcho(buffer, offset, count, sampleRate); break;
            case 5: ProcessReverb(buffer, offset, count); break;
            case 6: ProcessTelephone(buffer, offset, count, sampleRate); break;
            case 7: ProcessTremolo(buffer, offset, count, sampleRate); break;
            case 8: ProcessUnderwater(buffer, offset, count, sampleRate); break;
            case 9: ProcessMegaphone(buffer, offset, count, sampleRate); break;
            case 10: ProcessVibrato(buffer, offset, count, sampleRate); break;
            case 11: ProcessDemon(buffer, offset, count, sampleRate); break;
        }
    }

    /// <summary>
    /// Сдвиг высоты тона через метод переменной задержки (Doppler-эффект).
    /// Две точки чтения с кроссфейдом по косинусу исключают щелчки.
    /// </summary>
    private void ProcessPitch(float[] buffer, int offset, int count, float ratio)
    {
        int maxDelay = _pitchBuf.Length / 2;
        float phaseInc = (1f - ratio) / maxDelay;
        float len = _pitchBuf.Length;

        for (int i = offset; i < offset + count; i++)
        {
            _pitchBuf[_pitchWritePos] = buffer[i];
            _pitchWritePos = (_pitchWritePos + 1) % _pitchBuf.Length;

            float delay1 = _delayPhase * maxDelay;
            float delay2 = ((_delayPhase + 0.5f) % 1f) * maxDelay;

            float s1 = ReadInterp(_pitchWritePos - delay1);
            float s2 = ReadInterp(_pitchWritePos - delay2);

            float w1 = 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * _delayPhase));
            buffer[i] = s1 * w1 + s2 * (1f - w1);

            _delayPhase += phaseInc;
            if (_delayPhase >= 1f) _delayPhase -= 1f;
            if (_delayPhase < 0f) _delayPhase += 1f;
        }

        float ReadInterp(float pos)
        {
            float norm = pos - len * (float)Math.Floor(pos / len);
            int idx = (int)norm;
            float frac = norm - idx;
            int next = (idx + 1) % _pitchBuf.Length;
            return _pitchBuf[idx] * (1f - frac) + _pitchBuf[next] * frac;
        }
    }

    /// <summary>Робот: кольцевая модуляция несущей частотой 40–100 Гц.</summary>
    private void ProcessRobot(float[] buffer, int offset, int count, int sampleRate)
    {
        float freq = 40f + Amount * 60f;
        double inc = 2.0 * Math.PI * freq / sampleRate;
        float mix = 0.35f + Amount * 0.4f;

        for (int i = offset; i < offset + count; i++)
        {
            float mod = (float)Math.Sin(_robotPhase);
            _robotPhase += inc;
            if (_robotPhase > 2.0 * Math.PI) _robotPhase -= 2.0 * Math.PI;

            buffer[i] = buffer[i] * (1f - mix * 0.5f) + buffer[i] * mod * mix * 0.5f;
        }
    }

    /// <summary>Эхо: линия задержки с обратной связью.</summary>
    private void ProcessEcho(float[] buffer, int offset, int count, int sampleRate)
    {
        int delay = (int)(sampleRate * 0.22);
        if (delay >= _echoBuf.Length) delay = _echoBuf.Length - 1;
        float feedback = 0.3f + Amount * 0.4f;

        for (int i = offset; i < offset + count; i++)
        {
            int rp = (_echoWritePos - delay + _echoBuf.Length) % _echoBuf.Length;
            float delayed = _echoBuf[rp];
            buffer[i] = buffer[i] * 0.75f + delayed * 0.25f;
            _echoBuf[_echoWritePos] = buffer[i] + delayed * feedback;
            _echoWritePos = (_echoWritePos + 1) % _echoBuf.Length;
        }
    }

    /// <summary>Космос: реверберация Шрёдера (4 гребёнки + 2 всехпропускающих).</summary>
    private void ProcessReverb(float[] buffer, int offset, int count)
    {
        float fb = 0.72f + Amount * 0.13f;
        float wet = 0.18f + Amount * 0.3f;

        for (int i = offset; i < offset + count; i++)
        {
            float input = buffer[i];
            float comb = Comb(input, _comb1, ref _c1, fb)
                       + Comb(input, _comb2, ref _c2, fb)
                       + Comb(input, _comb3, ref _c3, fb)
                       + Comb(input, _comb4, ref _c4, fb);
            comb *= 0.25f;
            comb = Allpass(comb, _ap1, ref _a1, 0.7f);
            comb = Allpass(comb, _ap2, ref _a2, 0.7f);
            buffer[i] = input * (1f - wet) + comb * wet;
        }
    }

    private static float Comb(float input, float[] buf, ref int idx, float fb)
    {
        float output = buf[idx];
        buf[idx] = input + output * fb;
        idx = (idx + 1) % buf.Length;
        return output;
    }

    private static float Allpass(float input, float[] buf, ref int idx, float fb)
    {
        float delayed = buf[idx];
        buf[idx] = input + delayed * fb;
        idx = (idx + 1) % buf.Length;
        return delayed - input * fb;
    }

    /// <summary>Телефон: полосовой фильтр (300–3400 Гц) + лёгкие искажения.</summary>
    private void ProcessTelephone(float[] buffer, int offset, int count, int sampleRate)
    {
        if (_telSr != sampleRate)
        {
            _telHp = BiQuadFilter.HighPass(sampleRate, 400f, 0.7f);
            _telLp = BiQuadFilter.LowPass(sampleRate, 3400f, 0.7f);
            _telSr = sampleRate;
        }
        if (_telHp == null || _telLp == null) return;

        for (int i = offset; i < offset + count; i++)
        {
            float s = _telHp.Transform(buffer[i]);
            s = _telLp.Transform(s);
            s = (float)Math.Tanh(s * 3f) * 0.5f;
            buffer[i] = s * (0.7f + Amount * 0.3f);
        }
    }

    /// <summary>Тремоло: пульсация громкости на низкой частоте (LFO 4–10 Гц).</summary>
    private void ProcessTremolo(float[] buffer, int offset, int count, int sampleRate)
    {
        float freq = 4f + Amount * 6f;
        double inc = 2.0 * Math.PI * freq / sampleRate;
        float depth = 0.3f + Amount * 0.6f;

        for (int i = offset; i < offset + count; i++)
        {
            float lfo = (float)Math.Sin(_tremoloPhase);
            _tremoloPhase += inc;
            if (_tremoloPhase > 2.0 * Math.PI) _tremoloPhase -= 2.0 * Math.PI;

            buffer[i] *= 1f - depth * 0.5f + depth * 0.5f * lfo;
        }
    }

    /// <summary>Под водой: низкочастотный фильтр с плавающей амплитудой.</summary>
    private void ProcessUnderwater(float[] buffer, int offset, int count, int sampleRate)
    {
        if (_underSr != sampleRate)
        {
            _underLp = BiQuadFilter.LowPass(sampleRate, 600f, 0.8f);
            _underSr = sampleRate;
        }
        if (_underLp == null) return;

        float lfoInc = 2.0f * (float)Math.PI * 0.3f / sampleRate;

        for (int i = offset; i < offset + count; i++)
        {
            float lfo = (float)Math.Sin(_underPhase);
            _underPhase += lfoInc;
            buffer[i] = _underLp.Transform(buffer[i]);
            buffer[i] *= 0.85f + Amount * 0.15f * lfo;
        }
    }

    /// <summary>Мегафон: узкая полоса (800–3500 Гц) + искажения.</summary>
    private void ProcessMegaphone(float[] buffer, int offset, int count, int sampleRate)
    {
        if (_megaSr != sampleRate)
        {
            _megaHp = BiQuadFilter.HighPass(sampleRate, 800f, 0.9f);
            _megaLp = BiQuadFilter.LowPass(sampleRate, 3500f, 0.9f);
            _megaSr = sampleRate;
        }
        if (_megaHp == null || _megaLp == null) return;

        float drive = 2f + Amount * 4f;

        for (int i = offset; i < offset + count; i++)
        {
            float s = _megaHp.Transform(buffer[i]);
            s = _megaLp.Transform(s);
            buffer[i] = (float)Math.Tanh(s * drive) * 0.7f;
        }
    }

    /// <summary>Вибрато: периодическое изменение высоты тона.</summary>
    private void ProcessVibrato(float[] buffer, int offset, int count, int sampleRate)
    {
        float rate = 5f + Amount * 4f;
        float depth = 0.001f + Amount * 0.002f;
        double inc = 2.0 * Math.PI * rate / sampleRate;

        for (int i = offset; i < offset + count; i++)
        {
            _pitchBuf[_pitchWritePos] = buffer[i];
            _pitchWritePos = (_pitchWritePos + 1) % _pitchBuf.Length;

            float lfo = (float)Math.Sin(_vibratoPhase);
            _vibratoPhase += inc;
            if (_vibratoPhase > 2.0 * Math.PI) _vibratoPhase -= 2.0 * Math.PI;

            float delay = depth * sampleRate * (1f + lfo);
            float readPos = _pitchWritePos - delay;
            buffer[i] = ReadInterpStatic(_pitchBuf, readPos);
        }
    }

    /// <summary>Демон: сильное понижение тона + тяжёлые искажения.</summary>
    private void ProcessDemon(float[] buffer, int offset, int count, int sampleRate)
    {
        ProcessPitch(buffer, offset, count, 0.6f - Amount * 0.25f);
        float drive = 3f + Amount * 5f;
        for (int i = offset; i < offset + count; i++)
            buffer[i] = (float)Math.Tanh(buffer[i] * drive) * 0.65f;
    }

    private double _vibratoPhase = 0;

    private static float ReadInterpStatic(float[] buf, float pos)
    {
        float len = buf.Length;
        float norm = pos - len * (float)Math.Floor(pos / len);
        int idx = (int)norm;
        float frac = norm - idx;
        int next = (idx + 1) % buf.Length;
        return buf[idx] * (1f - frac) + buf[next] * frac;
    }

    public void Reset()
    {
        Array.Clear(_pitchBuf, 0, _pitchBuf.Length);
        Array.Clear(_echoBuf, 0, _echoBuf.Length);
        Array.Clear(_comb1, 0, _comb1.Length);
        Array.Clear(_comb2, 0, _comb2.Length);
        Array.Clear(_comb3, 0, _comb3.Length);
        Array.Clear(_comb4, 0, _comb4.Length);
        Array.Clear(_ap1, 0, _ap1.Length);
        Array.Clear(_ap2, 0, _ap2.Length);
        _pitchWritePos = _echoWritePos = 0;
        _c1 = _c2 = _c3 = _c4 = _a1 = _a2 = 0;
        _delayPhase = 0;
        _robotPhase = 0;
        _telSr = 0;
        _tremoloPhase = 0;
        _underSr = 0; _underPhase = 0; _underLp = null;
        _megaSr = 0; _megaHp = null; _megaLp = null;
        _vibratoPhase = 0;
    }
}
