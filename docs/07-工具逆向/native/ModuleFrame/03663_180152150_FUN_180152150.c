
void FUN_180152150(undefined8 *param_1)

{
  void *pvVar1;
  void *pvVar2;
  
  pvVar1 = (void *)*param_1;
  if (pvVar1 != (void *)0x0) {
    for (pvVar2 = pvVar1; pvVar2 != (void *)param_1[1]; pvVar2 = (void *)((longlong)pvVar2 + 0x10))
    {
      if (*(int *)((longlong)pvVar2 + 8) != 0) {
                    /* WARNING: Subroutine does not return */
        terminate();
      }
    }
    operator_delete(pvVar1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

