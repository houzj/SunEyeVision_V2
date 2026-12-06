
void FUN_1801576e0(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  longlong lVar1;
  char *pcVar2;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,2,param_1 + 8,param_4,0xfffffffffffffffe);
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
  FUN_180159fb0(param_4,pcVar2,pcVar2 + lVar1);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

