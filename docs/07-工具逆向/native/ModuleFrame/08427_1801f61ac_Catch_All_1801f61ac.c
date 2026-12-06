
void Catch_All_1801f61ac(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar1 = *(undefined8 **)(param_2 + 0x60);
  for (puVar2 = *(undefined8 **)(param_2 + 0x68); puVar2 != puVar1; puVar2 = puVar2 + 4) {
    if (7 < (ulonglong)puVar2[3]) {
      operator_delete((void *)*puVar2);
    }
    puVar2[3] = 7;
    puVar2[2] = 0;
    *(undefined2 *)puVar2 = 0;
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

