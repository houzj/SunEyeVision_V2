
bool FUN_180645000(undefined8 param_1,char *param_2,longlong param_3,longlong param_4,
                  longlong *param_5,longlong param_6,longlong param_7,longlong *param_8)

{
  byte bVar1;
  longlong lVar2;
  uint uVar3;
  byte *pbVar4;
  int iVar5;
  
  *param_5 = param_3;
  *param_8 = param_6;
  lVar2 = *param_5;
  do {
    if ((lVar2 == param_4) || (*param_8 == param_7)) goto code_r0x0001806450f2;
    pbVar4 = (byte *)*param_5;
    bVar1 = *pbVar4;
    if (bVar1 < 0x80) {
      uVar3 = (uint)bVar1;
      *param_5 = (longlong)(pbVar4 + 1);
    }
    else {
      if (bVar1 < 0xc0) {
        *param_5 = *param_5 + 1;
        return (bool)2;
      }
      uVar3 = (uint)bVar1;
      if (bVar1 < 0xe0) {
        uVar3 = uVar3 & 0x1f;
        iVar5 = 1;
      }
      else if (bVar1 < 0xf0) {
        uVar3 = uVar3 & 0xf;
        iVar5 = 2;
      }
      else if (bVar1 < 0xf8) {
        uVar3 = uVar3 & 7;
        iVar5 = 3;
      }
      else {
        uVar3 = uVar3 & 3;
        iVar5 = 5 - (uint)(bVar1 < 0xfc);
        if (iVar5 == 0) {
          *param_5 = (longlong)(pbVar4 + 1);
          goto code_r0x0001806450d0;
        }
      }
      if (param_4 - (longlong)pbVar4 < (longlong)(iVar5 + 1)) {
code_r0x0001806450f2:
        return param_3 == *param_5;
      }
      pbVar4 = pbVar4 + 1;
      *param_5 = (longlong)pbVar4;
      for (; 0 < iVar5; iVar5 = iVar5 + -1) {
        bVar1 = *pbVar4;
        if (0x3f < (byte)(bVar1 + 0x80)) {
          return (bool)2;
        }
        pbVar4 = pbVar4 + 1;
        *param_5 = (longlong)pbVar4;
        uVar3 = bVar1 & 0x3f | uVar3 << 6;
      }
    }
code_r0x0001806450d0:
    if (*param_2 == '\0') {
      *param_2 = '\x01';
    }
    if (0x10ffff < uVar3) {
      return (bool)2;
    }
    *(short *)*param_8 = (short)uVar3;
    *param_8 = *param_8 + 2;
    lVar2 = *param_5;
  } while( true );
}

