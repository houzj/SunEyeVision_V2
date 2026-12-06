
undefined8 FUN_1805e5840(longlong param_1,longlong *param_2)

{
  int iVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  
  iVar4 = 0;
  for (puVar2 = *(undefined8 **)*param_2; puVar2 != (undefined8 *)*param_2;
      puVar2 = (undefined8 *)*puVar2) {
    if ((8 < *(uint *)(puVar2 + 2)) || ((0x1a8U >> (*(uint *)(puVar2 + 2) & 0x1f) & 1) == 0)) {
      iVar4 = iVar4 + 1;
    }
  }
  iVar1 = *(int *)(param_1 + 0x7d4d0);
  if (iVar1 < iVar4) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      FUN_18057a4b0(0x180879360,4,&UNK_1807d8ea8,&UNK_1807d8ed8,0x16e6,iVar4,iVar1);
    }
    return 0xe0000301;
  }
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      uRam0000000180879368 = 0;
      uRam0000000180879370 = 0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    FUN_18057a4b0(0x180879360,1,&UNK_1807d8f98,&UNK_1807d8ed8,0x16e9,iVar4,iVar1);
  }
  return 0;
}

