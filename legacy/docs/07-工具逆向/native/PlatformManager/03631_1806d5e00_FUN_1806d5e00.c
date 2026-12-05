
int * FUN_1806d5e00(longlong *param_1,int *param_2,longlong *param_3)

{
  longlong *plVar1;
  int iVar2;
  longlong *plVar3;
  char cVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong lStackX_8;
  int iStack_28;
  int iStack_24;
  int iStack_20;
  int iStack_1c;
  
  FUN_1806d6070(param_1,&iStack_28,*param_1,param_3);
  iVar2 = iStack_28;
  if ((iStack_28 != 0) && (*(char *)(*param_1 + 0x28) != '\0')) {
    switch(iStack_28) {
    default:
      lVar7 = 0;
      break;
    case 1:
    case 4:
    case 6:
      lVar7 = *(longlong *)(CONCAT44(iStack_1c,iStack_20) + 0x10);
      break;
    case 2:
      lVar7 = *(longlong *)(CONCAT44(iStack_1c,iStack_20) + 0x30);
      break;
    case 3:
    case 7:
      lVar7 = *(longlong *)(*(longlong *)(CONCAT44(iStack_1c,iStack_20) + 0x10) + 0x10);
      break;
    case 5:
      lVar7 = *(longlong *)(*(longlong *)(CONCAT44(iStack_1c,iStack_20) + 0x18) + 0x10);
      break;
    case 8:
      lVar7 = CONCAT44(iStack_1c,iStack_20);
    }
    lStackX_8 = lVar7;
    if ((lVar7 == param_1[0xb]) ||
       (lVar5 = func_0x0001806e28c0(param_1 + 0xd,&lStackX_8), lVar5 != 0)) {
      FUN_1806e31f0(param_1 + 0xf,&lStackX_8);
    }
    else {
      if (iVar2 == 8) {
        cVar4 = FUN_1806d8970(param_1,param_1[0xb],param_3);
        if (cVar4 != '\0') goto DAT_1806d5fac;
        plVar6 = *(longlong **)param_1[0xd];
        if (plVar6 != (longlong *)param_1[0xd]) {
          do {
            if ((plVar6[4] != 0) &&
               (cVar4 = FUN_1806d8970(param_1,plVar6[4],param_3), cVar4 != '\0'))
            goto DAT_1806d5fac;
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              plVar1 = (longlong *)plVar6[2];
              if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
                cVar4 = *(char *)(*plVar1 + 0x19);
                plVar6 = plVar1;
                plVar1 = (longlong *)*plVar1;
                while (cVar4 == '\0') {
                  cVar4 = *(char *)(*plVar1 + 0x19);
                  plVar6 = plVar1;
                  plVar1 = (longlong *)*plVar1;
                }
              }
              else {
                cVar4 = *(char *)(plVar6[1] + 0x19);
                plVar3 = (longlong *)plVar6[1];
                plVar1 = plVar6;
                while ((plVar6 = plVar3, cVar4 == '\0' && (plVar1 == (longlong *)plVar6[2]))) {
                  cVar4 = *(char *)(plVar6[1] + 0x19);
                  plVar3 = (longlong *)plVar6[1];
                  plVar1 = plVar6;
                }
              }
            }
          } while (plVar6 != (longlong *)param_1[0xd]);
        }
      }
      param_1[0x11] = lVar7;
      iStack_28 = iRam000000018085cdd0;
      iStack_24 = iRam000000018085cdd4;
      iStack_20 = iRam000000018085cdd8;
      iStack_1c = iRam000000018085cddc;
      if (param_1 + 0x12 != param_3) {
        FUN_180577f30(param_1 + 0x12,param_3,0,0xffffffffffffffff);
        iStack_28 = iRam000000018085cdd0;
        iStack_24 = iRam000000018085cdd4;
        iStack_20 = iRam000000018085cdd8;
        iStack_1c = iRam000000018085cddc;
      }
    }
  }
DAT_1806d5fac:
  *param_2 = iStack_28;
  param_2[1] = iStack_24;
  param_2[2] = iStack_20;
  param_2[3] = iStack_1c;
  return param_2;
}

