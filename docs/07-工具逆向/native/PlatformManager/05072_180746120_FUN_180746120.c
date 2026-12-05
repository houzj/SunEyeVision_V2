
undefined8 FUN_180746120(undefined8 param_1,int param_2,undefined8 param_3)

{
  bool bVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong lVar8;
  code *pcVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong unaff_GS_OFFSET;
  bool bVar12;
  
  bVar1 = false;
  if (param_2 == 0) {
    if (iRam0000000180879134 < 1) {
      return 0;
    }
    iRam0000000180879134 = iRam0000000180879134 + -1;
    lVar8 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x30) + 8);
    do {
      lVar4 = 0;
      LOCK();
      bVar12 = lRam0000000180976988 == 0;
      lVar2 = lVar8;
      if (!bVar12) {
        lVar4 = lRam0000000180976988;
        lVar2 = lRam0000000180976988;
      }
      lRam0000000180976988 = lVar2;
      UNLOCK();
      if (bVar12) goto code_r0x00018074618f;
    } while (lVar4 != lVar8);
    bVar1 = true;
code_r0x00018074618f:
    if (iRam0000000180976990 == 2) {
      plVar5 = (longlong *)DecodePointer(uRam00000001809769a8);
      if (plVar5 != (longlong *)0x0) {
        plVar6 = (longlong *)DecodePointer(uRam00000001809769a0);
        plVar7 = plVar6;
        while (plVar6 = plVar6 + -1, plVar5 <= plVar6) {
          if ((*plVar6 != 0) && (lVar8 = EncodePointer(), *plVar6 != lVar8)) {
            pcVar9 = (code *)DecodePointer(*plVar6);
            lVar8 = EncodePointer(0);
            *plVar6 = lVar8;
            (*pcVar9)();
            plVar10 = (longlong *)DecodePointer(uRam00000001809769a8);
            plVar11 = (longlong *)DecodePointer();
            if ((plVar5 != plVar10) || (plVar7 != plVar11)) {
              plVar6 = plVar11;
              plVar5 = plVar10;
              plVar7 = plVar11;
            }
          }
        }
        if (plVar5 != (longlong *)0xffffffffffffffff) {
          free(plVar5);
        }
        uRam00000001809769a0 = EncodePointer(0);
        uRam00000001809769a8 = uRam00000001809769a0;
      }
      iRam0000000180976990 = 0;
      if (!bVar1) {
        LOCK();
        lRam0000000180976988 = 0;
        UNLOCK();
      }
    }
    else {
      func_0x00018074674e(0x1f);
    }
  }
  else if (param_2 == 1) {
    bVar1 = false;
    lVar8 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x30) + 8);
    do {
      lVar4 = 0;
      LOCK();
      bVar12 = lRam0000000180976988 == 0;
      lVar2 = lVar8;
      if (!bVar12) {
        lVar4 = lRam0000000180976988;
        lVar2 = lRam0000000180976988;
      }
      lRam0000000180976988 = lVar2;
      UNLOCK();
      if (bVar12) goto code_r0x0001807462b5;
    } while (lVar4 != lVar8);
    bVar1 = true;
code_r0x0001807462b5:
    if (iRam0000000180976990 == 0) {
      iRam0000000180976990 = 1;
      iVar3 = func_0x000180746976(&UNK_180761048,&UNK_180761060);
      if (iVar3 != 0) {
        return 0;
      }
      func_0x000180746970(&UNK_180760ca0,&UNK_180761040);
      iRam0000000180976990 = 2;
    }
    else {
      func_0x00018074674e(0x1f);
    }
    if (!bVar1) {
      LOCK();
      lRam0000000180976988 = 0;
      UNLOCK();
    }
    if ((pcRam0000000180976998 != (code *)0x0) && (iVar3 = FUN_1807467b0(0x180976998), iVar3 != 0))
    {
      (*pcRam0000000180976998)(param_1,2,param_3);
    }
    iRam0000000180879134 = iRam0000000180879134 + 1;
  }
  return 1;
}

