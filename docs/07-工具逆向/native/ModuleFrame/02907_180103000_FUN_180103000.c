
void FUN_180103000(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  
  if (param_1 != (longlong *)0x0) {
    lVar2 = (**(code **)(*param_1 + 0x38))();
    if (lVar2 == 0) {
      FUN_180104620(param_1[1],param_1);
    }
    plVar1 = (longlong *)param_1[0xc];
    (**(code **)(*param_1 + 0x78))(param_1,0);
    (**(code **)(*plVar1 + 0x18))(plVar1,param_1);
  }
  return;
}

