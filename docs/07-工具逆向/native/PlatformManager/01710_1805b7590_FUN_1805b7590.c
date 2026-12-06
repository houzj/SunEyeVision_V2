
undefined8 FUN_1805b7590(longlong param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807d0010,&UNK_1807d0050,0x37f);
  }
  if (param_2 == 0) {
    return 0xe0000001;
  }
  _snprintf(param_2,0x7cfff,&UNK_1807d0040,*(undefined4 *)(param_1 + 0x174),
            *(undefined4 *)(param_1 + 0x178));
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807d00e0,&UNK_1807d0050,0x38c);
  }
  return 0;
}

