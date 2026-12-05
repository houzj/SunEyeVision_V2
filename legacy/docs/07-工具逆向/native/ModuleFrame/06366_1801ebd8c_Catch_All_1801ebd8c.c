
void Catch_All_1801ebd8c(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  plVar2 = *(longlong **)(param_2 + 0x60);
  if (*(longlong **)(param_2 + 0x68) != plVar2) {
    plVar3 = *(longlong **)(param_2 + 0x68) + 4;
    do {
      if (*plVar3 != 0) {
        FUN_180038f10();
        operator_delete((void *)*plVar3);
        *plVar3 = 0;
        plVar3[1] = 0;
        plVar3[2] = 0;
      }
      plVar1 = plVar3 + 3;
      plVar3 = plVar3 + 7;
    } while (plVar1 != plVar2);
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

