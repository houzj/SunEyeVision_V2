
void FUN_180660480(longlong param_1,longlong param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plStackX_18;
  
  plStackX_18 = param_3;
  while (plStackX_18 != param_4) {
    lVar4 = FUN_1805a2b50();
    lVar5 = *(longlong *)(param_1 + 8);
    if (lVar5 == 0xaaaaaaaaaaaaaa9) {
      lVar5 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    *(longlong *)(param_1 + 8) = lVar5 + 1;
    *(longlong *)(param_2 + 8) = lVar4;
    **(longlong **)(lVar4 + 8) = lVar4;
    if (*(char *)((longlong)plStackX_18 + 0x19) == '\0') {
      plVar2 = (longlong *)plStackX_18[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar2 + 0x19);
        plStackX_18 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plStackX_18 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar1 = *(char *)(plStackX_18[1] + 0x19);
        plVar3 = (longlong *)plStackX_18[1];
        plVar2 = plStackX_18;
        while ((plStackX_18 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plStackX_18[2]))) {
          cVar1 = *(char *)(plStackX_18[1] + 0x19);
          plVar3 = (longlong *)plStackX_18[1];
          plVar2 = plStackX_18;
        }
      }
    }
  }
  return;
}

