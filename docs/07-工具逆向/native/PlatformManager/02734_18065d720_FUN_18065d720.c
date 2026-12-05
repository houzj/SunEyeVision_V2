
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065d720(undefined4 param_1,longlong param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar8;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  int iStack_50;
  undefined4 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uVar7;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uVar7 = 0;
  uStack_48 = 0;
  uVar8 = uVar7;
  if (0 < *(int *)(param_2 + 0x20)) {
    do {
      lVar2 = *(longlong *)(uVar8 + 8 + *(longlong *)(param_2 + 0x28));
      if ((*(uint *)(lVar2 + 0x10) >> 6 & 1) != 0) {
        *(uint *)(lVar2 + 0x10) = *(uint *)(lVar2 + 0x10) & 0xffffffbf;
        uVar5 = *(undefined8 *)(lVar2 + 0x38);
        *(undefined8 *)(lVar2 + 0x38) = 0;
        uVar1 = *(undefined4 *)(*(longlong *)(uVar8 + 8 + *(longlong *)(param_2 + 0x28)) + 0x18);
        if ((uRam0000000180976944 & 1) == 0) {
          uRam0000000180976944 = uRam0000000180976944 | 1;
          puRam0000000180976948 = &UNK_1807ecd40;
          uRam0000000180976950 = 0;
          uRam0000000180976958 = 0;
          param_1 = FUN_180745c88(FUN_18075fac0);
        }
        iVar4 = FUN_1806b1700(param_1,uVar1,uVar5);
        param_1 = extraout_XMM0_Da;
        if (iVar4 != 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_58 = 0x429;
            iStack_50 = iVar4;
            FUN_18057a4b0(uVar5,4,&UNK_1807e6810,&UNK_1807e6b80);
          }
          break;
        }
      }
      uVar6 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar6;
      uVar8 = uVar8 + 8;
    } while ((int)uVar6 < *(int *)(param_2 + 0x20));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_78);
  return;
}

