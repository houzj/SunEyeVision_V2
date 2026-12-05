
void FUN_180158900(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  if (*(int *)(param_2 + 0x40) != 0) {
    lVar3 = 0;
    lVar2 = lVar3;
    if (**(char **)(param_2 + 0x38) != '\0') {
      lVar2 = -1;
      do {
        lVar2 = lVar2 + 1;
      } while ((*(char **)(param_2 + 0x38))[lVar2] != '\0');
    }
    FUN_180158cf0(local_30,lVar2,param_1 + 8,param_4,0xfffffffffffffffe);
    pcVar1 = *(char **)(param_2 + 0x38);
    if (*pcVar1 != '\0') {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (pcVar1[lVar3] != '\0');
    }
    FUN_180159fb0(param_4,pcVar1,pcVar1 + lVar3);
    if ((local_20 != 0) && (local_18 != 0)) {
      FUN_180159fb0(local_28,local_18,local_18 + local_20);
    }
  }
  return;
}

