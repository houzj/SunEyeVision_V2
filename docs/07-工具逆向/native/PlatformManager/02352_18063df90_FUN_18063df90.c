
void FUN_18063df90(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  longlong lVar1;
  char *pcVar2;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,2,param_1 + 8,param_4,0xfffffffffffffffe);
  pcVar2 = "AM";
  if (0xb < *(int *)(param_3 + 8)) {
    pcVar2 = "PM";
  }
  if (*pcVar2 == '\0') {
    lVar1 = 0;
  }
  else {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (pcVar2[lVar1] != '\0');
  }
  FUN_180647f00(param_4,pcVar2,pcVar2 + lVar1);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

