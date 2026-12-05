
void FUN_180001d20(void)

{
  longlong lVar1;
  
  lVar1 = FUN_180001128();
  if (lVar1 != 0) {
    *(undefined4 *)(lVar1 + 0x18) = 5;
  }
  return;
}

