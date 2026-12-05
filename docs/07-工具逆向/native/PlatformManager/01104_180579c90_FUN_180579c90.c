
undefined8 * FUN_180579c90(undefined8 param_1)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a980,0x40);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = &UNK_1807c5c50;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    puVar1[6] = 0;
    puVar1[2] = 0;
    *(undefined4 *)(puVar1 + 7) = 0;
  }
  FUN_1806f6240(param_1,puVar1,&UNK_180579da0);
  return puVar1;
}

