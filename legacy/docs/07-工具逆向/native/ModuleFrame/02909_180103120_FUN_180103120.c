
char * FUN_180103120(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  byte bVar2;
  
  if (*(char *)(param_1 + 0x68) != '\0') {
    pcVar1 = (char *)FUN_180102040(param_1 + 0x18,param_2,&DAT_18022fb7c,2,param_4);
    if (pcVar1 == (char *)0x0) {
      FUN_180104930(*(undefined8 *)(param_1 + 8),9,*(undefined4 *)(param_1 + 0x30),0);
    }
    return pcVar1;
  }
  bVar2 = (*(char *)(*(longlong *)(param_1 + 8) + 0x69) != '\0') + 2;
  if (*(int *)(*(longlong *)(param_1 + 8) + 0x70) == 1) {
    bVar2 = bVar2 | 4;
  }
  pcVar1 = (char *)FUN_180102040(param_1 + 0x18,param_2,&DAT_18022fb78,bVar2,param_4);
  if (pcVar1 == (char *)0x0) {
    FUN_180104930(*(undefined8 *)(param_1 + 8),8,*(undefined4 *)(param_1 + 0x30));
  }
  else if (*pcVar1 != '\0') {
    return pcVar1 + -1;
  }
  return (char *)0x0;
}

