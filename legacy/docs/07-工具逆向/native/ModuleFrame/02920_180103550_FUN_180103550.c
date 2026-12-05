
longlong FUN_180103550(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  char *pcVar2;
  char *pcVar3;
  
  if (param_2 == 0) {
    param_2 = param_1[1];
  }
  lVar1 = (**(code **)(*param_1 + 0x30))();
  if (lVar1 == 0) {
    pcVar2 = (char *)FUN_1801022b0(param_1 + 3);
  }
  else {
    pcVar2 = (char *)0x0;
  }
  lVar1 = FUN_180106340(param_2,param_2 + 0x288);
  pcVar3 = "xml version=\"1.0\" encoding=\"UTF-8\"";
  if (pcVar2 != (char *)0x0) {
    pcVar3 = pcVar2;
  }
  FUN_180101fb0(lVar1 + 0x18,pcVar3);
  return lVar1;
}

