
void FUN_18016b010(void)

{
  undefined1 *puVar1;
  
  puVar1 = operator_new(0x20);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(puVar1 + 0x18) = 0xf;
    *(undefined8 *)(puVar1 + 0x10) = 0;
    *puVar1 = 0;
    return;
  }
  return;
}

