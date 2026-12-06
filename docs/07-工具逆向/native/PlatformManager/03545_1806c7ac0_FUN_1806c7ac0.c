
void FUN_1806c7ac0(longlong *param_1)

{
  longlong lVar1;
  undefined1 auStackX_10 [8];
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  lVar1 = *param_1;
  if (lVar1 != 0) {
    FUN_1806e5610(lVar1);
    func_0x000180745cac(lVar1);
  }
  FUN_1806e30f0(param_1 + 6,auStackX_10,*(undefined8 *)param_1[6],(undefined8 *)param_1[6],uVar2);
  func_0x000180745cac(param_1[6]);
  lVar1 = param_1[4];
  if (lVar1 != 0) {
    FUN_1806c7d60(lVar1);
    func_0x000180745cac(lVar1);
  }
  return;
}

