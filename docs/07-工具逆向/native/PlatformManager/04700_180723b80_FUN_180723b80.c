
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723b80(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uVar3 = *(ulonglong *)(param_1 + 0x28);
  if ((uVar3 == 0) || (uVar3 < (ulonglong)(longlong)(*(int *)(param_1 + 0x38) * 2))) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,2,&UNK_180770460,0x497);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180770918);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  else {
    uVar3 = uVar3 - 2;
    puVar2 = (undefined8 *)(param_1 + 0x18);
    if (*(ulonglong *)(param_1 + 0x28) < uVar3) {
      FUN_180581f70(puVar2,uVar3 - *(ulonglong *)(param_1 + 0x28),0);
    }
    else {
      *(ulonglong *)(param_1 + 0x28) = uVar3;
      if (0xf < *(ulonglong *)(param_1 + 0x30)) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)((longlong)puVar2 + uVar3) = 0;
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

