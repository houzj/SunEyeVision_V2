
void FUN_18014b10c(void)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  
  lVar3 = func_0x00018014b0e0();
  if (lVar3 != 0) {
    iVar1 = QueueUserWorkItem(FUN_18014afd4,lVar3,0x10);
    if (iVar1 == 0) {
      uVar2 = GetLastError();
      FUN_180149034(uVar2,&UNK_1807c48d8);
    }
  }
  return;
}

