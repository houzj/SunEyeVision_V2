
longlong FUN_18007dcd0(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined1 local_res18 [16];
  longlong *local_18;
  longlong *local_10;
  
  FUN_18007e780(param_1,&local_18,param_2);
  lVar4 = 0;
  while (local_18 != local_10) {
    lVar4 = lVar4 + 1;
    if (*(char *)((longlong)local_18 + 0x19) == '\0') {
      plVar2 = (longlong *)local_18[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar2 + 0x19);
        local_18 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          local_18 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar1 = *(char *)(local_18[1] + 0x19);
        plVar3 = (longlong *)local_18[1];
        plVar2 = local_18;
        while ((local_18 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)local_18[2]))) {
          cVar1 = *(char *)(local_18[1] + 0x19);
          plVar3 = (longlong *)local_18[1];
          plVar2 = local_18;
        }
      }
    }
  }
  FUN_18007def0(param_1,local_res18);
  return lVar4;
}

