
undefined8 FUN_18007400c(void)

{
  undefined8 uVar1;
  
  if (lRam000000018085db30 == 0) {
    uVar1 = GetModuleHandleA(&UNK_180778420);
    lRam000000018085db30 = GetProcAddress(uVar1,&UNK_180778400);
  }
  return 0;
}

