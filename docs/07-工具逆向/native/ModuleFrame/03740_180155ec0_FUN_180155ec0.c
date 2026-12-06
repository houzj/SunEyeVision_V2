
void FUN_180155ec0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong lVar2;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  pcVar1 = (&PTR_s_TRACE_18021ae68)[*(int *)(param_2 + 0x10)];
  if (*pcVar1 == '\0') {
    lVar2 = 0;
  }
  else {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180158cf0(local_30,lVar2,param_1 + 8,param_4,0xfffffffffffffffe);
  FUN_180159fb0(param_4,pcVar1,pcVar1 + lVar2);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

