
void FUN_18075fe3c(void)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  while (puVar1 = puRam0000000180878bb0, puRam0000000180878bb0 != (undefined8 *)0x0) {
    puVar2 = puRam0000000180878bb0 + 1;
    puRam0000000180878bb0 = (undefined8 *)*puRam0000000180878bb0;
    puVar2 = (undefined8 *)(**(code **)(*(longlong *)*puVar2 + 0x10))();
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
    func_0x000180745cac(puVar1);
  }
  return;
}

