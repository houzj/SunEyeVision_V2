
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f3c90(undefined8 *param_1,byte *param_2)

{
  undefined8 uVar1;
  int iVar2;
  uint uVar3;
  longlong lVar4;
  int iVar5;
  int *piVar6;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar5 = 0;
  uStack_38 = 0;
  puStack_30 = param_1;
  iVar2 = func_0x0001806e3770();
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
        param_2 = (byte *)func_0x0001806f8d30(uVar1,param_2 + 1);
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
        param_2 = (byte *)FUN_1806f8b90(uVar1,param_2 + 1);
      }
      else if (iVar2 == 4) {
        for (uVar3 = *piVar6 << 3 | 3; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = (byte *)FUN_1806f3c90(*(undefined8 *)(piVar6 + 2),param_2 + 1);
        for (uVar3 = *piVar6 << 3 | 4; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
          *param_2 = (byte)uVar3 | 0x80;
          param_2 = param_2 + 1;
        }
        *param_2 = (byte)uVar3;
        param_2 = param_2 + 1;
      }
      param_1 = puStack_30;
      iVar5 = iVar5 + 1;
      lVar4 = lVar4 + 0x10;
      iVar2 = func_0x0001806e3770(puStack_30);
    } while (iVar5 < iVar2);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_58);
  return;
}

