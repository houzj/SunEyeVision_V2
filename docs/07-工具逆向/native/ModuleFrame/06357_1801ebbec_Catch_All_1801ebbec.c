
void Catch_All_1801ebbec(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar1 = *(undefined8 **)(param_2 + 0x60);
  for (puVar2 = *(undefined8 **)(param_2 + 0x68); puVar2 != puVar1; puVar2 = puVar2 + 0x12) {
    (**(code **)*puVar2)();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

