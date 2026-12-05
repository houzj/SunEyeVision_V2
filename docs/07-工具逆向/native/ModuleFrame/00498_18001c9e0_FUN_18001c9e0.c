
void FUN_18001c9e0(longlong *param_1)

{
  undefined8 *puVar1;
  
  if ((longlong *)*param_1 != (longlong *)0x0) {
    puVar1 = (undefined8 *)(**(code **)(*(longlong *)*param_1 + 0x10))();
    if (puVar1 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00018001ca06. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)*puVar1)(puVar1,1);
      return;
    }
  }
  return;
}

