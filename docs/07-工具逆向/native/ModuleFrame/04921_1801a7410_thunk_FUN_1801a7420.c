
void thunk_FUN_1801a7420(ulonglong param_1,byte *param_2)

{
  byte bVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  
  bVar1 = (byte)(param_1 >> 0x38);
  uVar3 = (uint)(param_1 >> 0x1c);
  uVar4 = (uint)param_1;
  if (bVar1 == 0) {
    if (uVar3 != 0) {
      if (0x3fff < uVar3) {
        if (0x1fffff < uVar3) {
          iVar2 = 8;
          goto LAB_1801a74eb;
        }
        iVar2 = 7;
        goto LAB_1801a74f6;
      }
      if (0x7f < uVar3) {
        iVar2 = 6;
        goto LAB_1801a7501;
      }
      iVar2 = 5;
      goto LAB_1801a750c;
    }
    if (uVar4 < 0x4000) {
      if (uVar4 < 0x80) {
        *param_2 = (byte)param_1 | 0x80;
        *param_2 = *param_2 & 0x7f;
        return;
      }
      iVar2 = 2;
      goto LAB_1801a752a;
    }
    if (0x1fffff < uVar4) {
      iVar2 = 4;
      goto LAB_1801a7514;
    }
    iVar2 = 3;
  }
  else {
    if (bVar1 < 0x80) {
      iVar2 = 9;
    }
    else {
      iVar2 = 10;
      param_2[9] = bVar1 >> 7 | 0x80;
    }
    param_2[8] = bVar1 | 0x80;
LAB_1801a74eb:
    param_2[7] = (byte)(param_1 >> 0x31) | 0x80;
LAB_1801a74f6:
    param_2[6] = (byte)(param_1 >> 0x2a) | 0x80;
LAB_1801a7501:
    param_2[5] = (byte)(param_1 >> 0x23) | 0x80;
LAB_1801a750c:
    param_2[4] = (byte)(param_1 >> 0x1c) | 0x80;
LAB_1801a7514:
    param_2[3] = (byte)(param_1 >> 0x15) | 0x80;
  }
  param_2[2] = (byte)(param_1 >> 0xe) | 0x80;
LAB_1801a752a:
  *param_2 = (byte)param_1 | 0x80;
  param_2[1] = (byte)(param_1 >> 7) | 0x80;
  param_2[(longlong)iVar2 + -1] = param_2[(longlong)iVar2 + -1] & 0x7f;
  return;
}

