
void Catch_All_1801f0610(undefined8 param_1,longlong param_2)

{
  undefined8 uVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  if (*(char *)((longlong)*(longlong **)(param_2 + 0x20) + 0x19) == '\0') {
    uVar1 = *(undefined8 *)(param_2 + 0x50);
    plVar3 = *(longlong **)(param_2 + 0x20);
    do {
      FUN_18003c700(uVar1);
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
    } while (*(char *)((longlong)plVar2 + 0x19) == '\0');
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

