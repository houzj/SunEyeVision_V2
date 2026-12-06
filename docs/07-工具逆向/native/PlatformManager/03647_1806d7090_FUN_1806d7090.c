
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d7090(longlong param_1,undefined8 param_2,undefined4 *param_3)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  lVar5 = 0;
  uStack_64 = 0;
  if (param_3 == (undefined4 *)0x0) {
    auStack_68[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_58,3,&UNK_1807679c0,0xa6);
    uVar2 = FUN_1806e5700(uVar2,&UNK_180765958);
    func_0x0001806e5630(auStack_68,uVar2);
    FUN_1806e55d0(auStack_58);
  }
  if (((*(longlong *)(param_1 + 0xa0) != 0) &&
      (lVar3 = FUN_1806d7230(*(undefined8 *)(param_1 + 0x98),param_2), lVar3 != 0)) &&
     (*(int *)(lVar3 + 0x30) - 3U < 2)) {
    *param_3 = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 8);
    param_3[2] = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 0xc);
    lVar4 = 2;
    if (*(int *)(lVar3 + 0x30) == 3) {
      lVar4 = lVar5;
    }
    param_3[1] = *(undefined4 *)(*(longlong *)(lVar3 + 0x38) + 8 + lVar4 * 4);
    param_3[3] = *(undefined4 *)
                  (*(longlong *)(lVar3 + 0x38) + 4 + (longlong)*(int *)(lVar3 + 0x30) * 4);
    if (param_3 + 4 != *(undefined4 **)(lVar3 + 0x48)) {
      FUN_180577f30(param_3 + 4,*(undefined4 **)(lVar3 + 0x48),0,0xffffffffffffffff);
    }
    if (param_3 + 0xc != *(undefined4 **)(lVar3 + 0x50)) {
      FUN_180577f30(param_3 + 0xc,*(undefined4 **)(lVar3 + 0x50),0,0xffffffffffffffff);
    }
    lVar4 = *(longlong *)(lVar3 + 0x68) + 8;
    if (*(longlong *)(lVar3 + 0x68) == 0) {
      lVar4 = lVar5;
    }
    iVar1 = *(int *)(lVar3 + 0x60);
    if (*(longlong *)(lVar3 + 0x68) != 0) {
      lVar5 = *(longlong *)(lVar3 + 0x68) + 8;
    }
    FUN_18058fdd0(param_3 + 0x14);
    FUN_1806c22c0(param_3 + 0x14,lVar5,lVar4 + (longlong)iVar1 * 8,auStack_68[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

