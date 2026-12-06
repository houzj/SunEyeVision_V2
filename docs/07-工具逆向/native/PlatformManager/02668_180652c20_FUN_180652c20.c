
undefined8 FUN_180652c20(longlong param_1,uint *param_2,char *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  if (*param_2 < 5) {
    if (param_3 != (char *)0x0) {
      if (*param_3 == '\0') {
        lVar3 = 0;
      }
      else {
        lVar3 = -1;
        do {
          lVar3 = lVar3 + 1;
        } while (param_3[lVar3] != '\0');
      }
      FUN_180577de0(param_1 + 0x58 + (longlong)(int)*param_2 * 0x20,param_3,lVar3);
      return 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807e5810,&UNK_1807e5910,0x51);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807e5930,&UNK_1807e5910,0x4c,*param_2);
    }
  }
  return 0xe0000001;
}

