
void FUN_1806f4590(longlong *param_1)

{
  longlong *plVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  longlong lStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  uVar5 = 0xfffffffffffffffe;
  plVar1 = (longlong *)(**(code **)(*param_1 + 0xa8))();
  lStack_20 = 0;
  lStack_18 = 0;
  uVar3 = 0;
  uStack_10 = 0;
  (**(code **)(*plVar1 + 0x78))(plVar1,param_1,&lStack_20,*plVar1,uVar5);
  uVar4 = uVar3;
  if (lStack_18 - lStack_20 >> 3 != 0) {
    do {
      (**(code **)(*plVar1 + 0x30))(plVar1,param_1,*(undefined8 *)(uVar4 + lStack_20));
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      uVar4 = uVar4 + 8;
    } while ((ulonglong)(longlong)(int)uVar2 < (ulonglong)(lStack_18 - lStack_20 >> 3));
  }
  plVar1 = (longlong *)(**(code **)(*plVar1 + 0x10))(plVar1,param_1);
  if (*plVar1 != 0) {
    FUN_1806f69a0(plVar1);
  }
  if (lStack_20 != 0) {
    func_0x000180745cac();
  }
  return;
}

