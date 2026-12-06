
undefined8 FUN_1800743a0(void)

{
  undefined8 uVar1;
  
  uVar1 = GetModuleHandleA(&UNK_180778420);
  lRam000000018085db40 = GetProcAddress(uVar1,&UNK_180778490);
  if (lRam000000018085db40 == 0) {
    uVar1 = GetModuleHandleA(&UNK_180778480);
    lRam000000018085db40 = GetProcAddress(uVar1,&UNK_180778470);
  }
  return 0;
}

