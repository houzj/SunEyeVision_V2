
void FUN_180148bf0(longlong param_1)

{
  undefined8 *puVar1;
  
  _Mtx_destroy(param_1 + 0x18);
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180148c19. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)*puVar1)(puVar1,1);
    return;
  }
  return;
}

