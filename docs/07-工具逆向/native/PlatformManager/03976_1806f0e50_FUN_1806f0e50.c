
undefined8 FUN_1806f0e50(undefined8 *param_1,undefined8 param_2)

{
  byte *pbVar1;
  ulonglong uStack_18;
  char cStack_10;
  
  pbVar1 = (byte *)*param_1;
  if (pbVar1 < (byte *)param_1[1]) {
    if (*pbVar1 < 0x80) {
      uStack_18 = (ulonglong)*pbVar1;
      *param_1 = pbVar1 + 1;
      goto code_r0x0001806f0e76;
    }
  }
  FUN_1806f7fc0(param_1,&uStack_18);
  if (cStack_10 == '\0') {
    return 0;
  }
code_r0x0001806f0e76:
  *(bool *)param_2 = uStack_18 != 0;
  return 1;
}

