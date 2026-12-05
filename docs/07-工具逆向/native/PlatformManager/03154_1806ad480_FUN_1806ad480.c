
void FUN_1806ad480(longlong param_1,undefined8 param_2,ulonglong param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lStackX_8;
  
  uVar2 = param_3 & 0xffffffff;
  if (*(char *)(param_1 + 0x50) == '\0') {
    lStackX_8 = 0x180879250;
    FUN_1806ac080(param_1 + 0x38,&lStackX_8,param_3,param_4,0xfffffffffffffffe);
    lVar1 = lStackX_8;
    fprintf(param_2,&UNK_1807cb88c,lStackX_8 + 0x10);
    if (lVar1 != 0x180879250) {
      ___V_YAXPEAX_Z(lVar1);
    }
  }
  else {
    fprintf(param_2,&UNK_1807d1954);
    if (0 < (int)param_3) {
      do {
        fprintf(param_2,&UNK_1807d194c);
        uVar2 = uVar2 - 1;
      } while (uVar2 != 0);
    }
    fprintf(param_2,&UNK_1807eca10,*(longlong *)(param_1 + 0x38) + 0x10);
  }
  return;
}

