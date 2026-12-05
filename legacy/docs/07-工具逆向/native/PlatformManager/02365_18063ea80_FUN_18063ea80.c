
void FUN_18063ea80(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  if (*(int *)(param_2 + 0x40) != 0) {
    lVar3 = 0;
    lVar2 = lVar3;
    if (**(char **)(param_2 + 0x48) != '\0') {
      lVar2 = -1;
      do {
        lVar2 = lVar2 + 1;
      } while ((*(char **)(param_2 + 0x48))[lVar2] != '\0');
    }
    FUN_18063d0a0(auStack_30,lVar2,param_1 + 8,param_4,0xfffffffffffffffe);
    pcVar1 = *(char **)(param_2 + 0x48);
    if (*pcVar1 != '\0') {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (pcVar1[lVar3] != '\0');
    }
    FUN_180647f00(param_4,pcVar1,pcVar1 + lVar3);
    if ((lStack_20 != 0) && (lStack_18 != 0)) {
      FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
    }
  }
  return;
}

