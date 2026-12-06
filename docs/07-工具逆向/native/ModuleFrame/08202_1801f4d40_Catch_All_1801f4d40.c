
undefined8 Catch_All_1801f4d40(void)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed","CModuleRstCache::AddModuleRstCache",
                  0x306);
  }
  return 0x1800cbad6;
}

