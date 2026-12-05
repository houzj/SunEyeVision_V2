
void FUN_1801468c0(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  lVar1 = *(longlong *)(param_1 + 0x10);
  uVar2 = **(undefined8 **)(lVar1 + 0x248);
  uVar3 = func_0x000180148640();
  *(undefined4 *)(lVar1 + 600) = uVar3;
  uVar4 = func_0x000180746094(0xa0);
  *(undefined8 *)(lVar1 + 0x260) = uVar4;
  func_0x00018014872c(*(undefined8 *)(lVar1 + 0x248),*(undefined8 *)(lVar1 + 0x260),FUN_180147c40);
  uVar4 = func_0x000180746094(0x40);
  **(undefined8 **)(lVar1 + 0x248) = uVar4;
  FUN_180145d8c(**(undefined8 **)(lVar1 + 0x248));
  FUN_18014f240(uVar2);
  FUN_180148e5c(*(undefined8 *)(lVar1 + 0x248),0);
  return;
}

