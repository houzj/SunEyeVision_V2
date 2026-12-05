
void FUN_18071c420(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_18 [16];
  
  plVar1 = (longlong *)*param_1;
  if ((longlong *)*plVar1 != plVar1) {
    lVar2 = plVar1[1];
    do {
      lVar3 = *(longlong *)*param_1;
      FUN_18071a710(param_1,auStack_18,lVar3 + 0x10,lVar3);
    } while (lVar3 != lVar2);
  }
  return;
}

