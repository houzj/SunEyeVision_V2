
void Catch_All_1801f54f0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  plVar3 = *(longlong **)(param_2 + 0x20);
  if (plVar3 != *(longlong **)(param_2 + 0x60)) {
    lVar1 = *(longlong *)(param_2 + 0x50);
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_2 + 0x58) + 8);
      *(longlong *)plVar2[1] = *plVar2;
      *(longlong *)(*plVar2 + 8) = plVar2[1];
      FUN_1800cdbc0(plVar2 + 2);
      operator_delete(plVar2);
      plVar2 = (longlong *)(lVar1 + 8);
      *plVar2 = *plVar2 + -1;
      plVar3 = (longlong *)*plVar3;
    } while (plVar3 != (longlong *)*(longlong *)(param_2 + 0x60));
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

