
void Catch_All_1801eb5cc(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar1 = *(undefined8 **)(param_2 + 0x40);
  for (puVar2 = *(undefined8 **)(param_2 + 0x58); puVar2 != puVar1; puVar2 = puVar2 + 0xe) {
    (**(code **)*puVar2)();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

