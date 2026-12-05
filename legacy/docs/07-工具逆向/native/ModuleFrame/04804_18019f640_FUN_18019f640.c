
int FUN_18019f640(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 uVar4;
  uint uVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 local_40 [16];
  void *local_30;
  longlong lStack_28;
  undefined8 local_20;
  
  plVar3 = (longlong *)
           (**(code **)(*param_1 + 0xb0))(param_1,local_40,param_3,param_4,0xfffffffffffffffe);
  lVar1 = *plVar3;
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  uVar6 = 0;
  local_30 = (void *)0x0;
  lStack_28 = 0;
  local_20 = 0;
  (**(code **)(*plVar3 + 0x78))(plVar3,param_1,&local_30);
  uVar5 = 0;
  uVar8 = uVar6;
  uVar9 = uVar6;
  if (lStack_28 - (longlong)local_30 >> 3 != 0) {
    do {
      iVar2 = FUN_18019fa00(*(undefined8 *)(uVar9 + (longlong)local_30),param_1);
      uVar5 = (int)uVar6 + iVar2;
      uVar6 = (ulonglong)uVar5;
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
      uVar9 = uVar9 + 8;
    } while ((ulonglong)(longlong)(int)uVar7 < (ulonglong)(lStack_28 - (longlong)local_30 >> 3));
  }
  if (*(char *)(*(longlong *)(lVar1 + 0x20) + 0x48) == '\0') {
    uVar4 = (**(code **)(*plVar3 + 8))(plVar3,param_1);
    iVar2 = FUN_18019f750(uVar4);
  }
  else {
    uVar4 = (**(code **)(*plVar3 + 8))();
    iVar2 = FUN_18019f930(uVar4);
  }
  if (local_30 != (void *)0x0) {
    operator_delete(local_30);
  }
  return uVar5 + iVar2;
}

