
ulonglong FUN_180595f80(void)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  undefined8 in_stack_00000028;
  undefined8 in_stack_00000030;
  undefined8 in_stack_00000038;
  
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    FUN_18057a640();
    FUN_180745c88(&UNK_18075e4f0);
  }
  uVar3 = FUN_18057da80();
  if (((int)uVar3 != 0) && (iVar2 = GetLastError(), uVar3 = uVar3 & 0xffffffff, iVar2 == 0x70)) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807cadf0,&UNK_1807cadd0,CONCAT44(in_stack_00000028._4_4_,0x7a5),
                    CONCAT44(in_stack_00000030._4_4_,0x70),in_stack_00000038);
    }
    uVar3 = 0xe000020c;
  }
  return uVar3;
}

