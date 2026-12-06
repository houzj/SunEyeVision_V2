
undefined4 FUN_180590af0(undefined8 param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  
  uVar3 = 0xe00000ff;
  switch(param_2) {
  case 0:
    return 0;
  case 1:
    uVar3 = 0xe0000001;
    break;
  case 2:
  case 3:
  case 5:
    uVar3 = 0xe0000719;
    break;
  case 6:
  case 7:
    uVar3 = 0xe000000f;
    break;
  case 8:
    uVar3 = 0xe0000710;
    break;
  case 9:
    uVar3 = 0xe0000707;
    break;
  case 10:
    uVar3 = 0xe000070a;
    break;
  case 0xb:
    uVar3 = 0xe000070f;
    break;
  case 0xd:
    uVar3 = 0xe000071a;
    break;
  case 0xe:
    uVar3 = 0xe0000720;
  }
  cVar1 = FUN_18057a5b0(3);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,3,&UNK_1807cb420,&UNK_1807cb3e0,0x13e,param_2,uVar3);
  }
  return uVar3;
}

