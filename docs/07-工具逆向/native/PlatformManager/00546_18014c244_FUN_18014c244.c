
void FUN_18014c244(void)

{
  undefined4 uVar1;
  ulonglong uVar2;
  
  uVar2 = CreateEventA(0,1,1);
  if (uVar2 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c48f0);
  }
  func_0x000180746610(0x18085dd78,0,0x20);
  uRam000000018085dd90 = uVar2 | 1;
  return;
}

