
void FUN_1806fc490(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong lStackX_8;
  longlong *plStackX_10;
  longlong *plStackX_18;
  undefined1 auStackX_20 [8];
  
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    lVar2 = *param_1;
    if (lVar2 == 0) {
      lStackX_8 = func_0x000180745d1e(0x30);
      if (lStackX_8 == 0) {
        lVar3 = 0;
      }
      else {
        lVar3 = FUN_1806f9b70(lStackX_8,0,0,0);
      }
    }
    else {
      lStackX_8 = FUN_1806f62a0(lVar2,0x180859bc0,0x30);
      plStackX_10 = (longlong *)lStackX_8;
      if (lStackX_8 == 0) {
        lVar3 = 0;
      }
      else {
        lVar3 = FUN_1806f9b70(lStackX_8,0,0,lVar2);
      }
      FUN_1806f6240(lVar2,lVar3,FUN_1806f99f0);
    }
    param_1[2] = lVar3;
  }
  else {
    lVar2 = *param_1;
    if (lVar2 == 0) {
      plVar1 = (longlong *)func_0x000180745d1e(0x50);
      plVar4 = (longlong *)0x0;
      if (plVar1 != (longlong *)0x0) {
        *plVar1 = 0;
        plVar1[1] = 0;
        plVar1[2] = 0;
        plStackX_10 = plVar1;
        lVar2 = FUN_1806fe760(plVar1,0,0);
        *plVar1 = lVar2;
        plVar4 = plVar1 + 3;
        *plVar4 = 0;
        plVar1[4] = 0;
        plVar1[5] = 0;
        plVar1[6] = 0;
        *(undefined4 *)(plVar1 + 9) = 0x3f800000;
        lStackX_8 = *plVar1;
        plVar1[4] = *plVar4;
        FUN_1806fe9f0(plVar4,&plStackX_18,*plVar4,0x10,&lStackX_8);
        plVar1[7] = 7;
        plVar1[8] = 8;
        FUN_1807000b0(plVar1,0);
        plVar4 = plVar1;
      }
    }
    else {
      plVar1 = (longlong *)FUN_1806f62a0(lVar2,0x180859a40,0x50);
      plVar4 = (longlong *)0x0;
      plStackX_10 = plVar1;
      plStackX_18 = plVar1;
      if (plVar1 != (longlong *)0x0) {
        *plVar1 = 0;
        plVar1[1] = 0;
        plVar1[2] = lVar2;
        lVar3 = FUN_1806fe760(plVar1,0,0);
        *plVar1 = lVar3;
        plVar4 = plVar1 + 3;
        *plVar4 = 0;
        plVar1[4] = 0;
        plVar1[5] = 0;
        plVar1[6] = lVar2;
        *(undefined4 *)(plVar1 + 9) = 0x3f800000;
        lStackX_8 = *plVar1;
        plVar1[4] = *plVar4;
        FUN_1806fe9f0(plVar4,auStackX_20,*plVar4,0x10,&lStackX_8);
        plVar1[7] = 7;
        plVar1[8] = 8;
        FUN_1807000b0(plVar1,0);
        plVar4 = plVar1;
      }
      FUN_1806f6240(lVar2,plVar4,FUN_1806f9d00);
    }
    param_1[2] = (longlong)plVar4;
  }
  return;
}

