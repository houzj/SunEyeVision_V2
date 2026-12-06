
void FUN_1801ad7f0(longlong *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong *_Memory;
  
  plVar1 = (longlong *)*param_1;
  _Memory = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (_Memory != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*_Memory;
      if (((int)_Memory[3] == 9) && (puVar2 = (undefined8 *)_Memory[2], puVar2 != (undefined8 *)0x0)
         ) {
        if (0xf < (ulonglong)puVar2[3]) {
          operator_delete((void *)*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
        operator_delete(puVar2);
      }
      if (param_1[2] == 0) {
        free(_Memory);
      }
      _Memory = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

