
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_1801a2420(undefined8 *param_1,byte *param_2)

{
  undefined8 uVar1;
  int iVar2;
  uint uVar3;
  longlong lVar4;
  int iVar5;
  int *piVar6;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  undefined8 *local_30;
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  iVar5 = 0;
  local_38 = 0;
  local_30 = param_1;
  iVar2 = FUN_180191bd0();
  if (0 < iVar2) {
    lVar4 = 0;
    do {
      piVar6 = (int *)(*(longlong *)*param_1 + lVar4);
      iVar2 = piVar6[1];
      if (iVar2 == 0) {
        uVar1 = *(undefined8 *)(piVar6 + 2);
        for (uVar3 = *piVar6 << 3; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = (byte *)thunk_FUN_1801a7420(uVar1,param_2 + 1);
      }
      else if (iVar2 == 1) {
        iVar2 = piVar6[2];
        for (uVar3 = *piVar6 << 3 | 5; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        *(int *)(param_2 + 1) = iVar2;
        param_2 = param_2 + 5;
      }
      else if (iVar2 == 2) {
        uVar1 = *(undefined8 *)(piVar6 + 2);
        for (uVar3 = *piVar6 << 3 | 1; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        *(undefined8 *)(param_2 + 1) = uVar1;
        param_2 = param_2 + 9;
      }
      else if (iVar2 == 3) {
        uVar1 = *(undefined8 *)(piVar6 + 2);
        for (uVar3 = *piVar6 << 3 | 2; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = (byte *)FUN_1801a7270(uVar1,param_2 + 1);
      }
      else if (iVar2 == 4) {
        for (uVar3 = *piVar6 << 3 | 3; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = (byte *)FUN_1801a2420(*(undefined8 *)(piVar6 + 2),param_2 + 1);
        for (uVar3 = *piVar6 << 3 | 4; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = param_2 + 1;
      }
      param_1 = local_30;
      iVar5 = iVar5 + 1;
      lVar4 = lVar4 + 0x10;
      iVar2 = FUN_180191bd0(local_30);
    } while (iVar5 < iVar2);
  }
  return param_2;
}

