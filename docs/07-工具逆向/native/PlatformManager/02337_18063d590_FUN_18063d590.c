
void FUN_18063d590(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong lVar2;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  pcVar1 = *(char **)(&UNK_1807c7360 + (longlong)*(int *)(param_3 + 0x10) * 8);
  if (*pcVar1 == '\0') {
    lVar2 = 0;
  }
  else {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_18063d0a0(auStack_30,lVar2,param_1 + 8,param_4,0xfffffffffffffffe);
  FUN_180647f00(param_4,pcVar1,pcVar1 + lVar2);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

