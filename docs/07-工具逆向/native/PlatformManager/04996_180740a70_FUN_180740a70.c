
undefined8 FUN_180740a70(undefined8 param_1,uint param_2)

{
  if (param_2 < 0x13000021) {
    if (param_2 == 0x13000020) {
      return 8;
    }
    if (param_2 == 0) {
      return 0;
    }
    if (param_2 != 0x2000003) {
      if (param_2 == 0x500001f) {
        return 2;
      }
      if (param_2 != 0x13000007) goto code_r0x000180740ae2;
    }
  }
  else if (param_2 != 0x13000031) {
    if (((param_2 + 0xddffffee < 3) || (param_2 == 0x2400000f)) || (param_2 == 0x51004005)) {
      return 9;
    }
code_r0x000180740ae2:
    FUN_180741530(&UNK_1807765d0);
    return 0xb;
  }
  return 10;
}

