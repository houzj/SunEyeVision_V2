
void FUN_180001c8c(int param_1)

{
  longlong lVar1;
  
  lVar1 = FUN_180001128();
  if (lVar1 != 0) {
    *(uint *)(lVar1 + 0x18) = (uint)(param_1 != 0);
  }
  return;
}

