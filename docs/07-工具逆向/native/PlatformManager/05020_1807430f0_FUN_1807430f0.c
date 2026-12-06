
int FUN_1807430f0(undefined4 *param_1,undefined4 *param_2)

{
  longlong lVar1;
  undefined4 *puVar2;
  undefined4 uVar3;
  int iVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong **pplVar7;
  int iVar8;
  bool bVar9;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  longlong *plStack_58;
  longlong lStack_50;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  longlong lStack_30;
  undefined1 auStack_20 [8];
  
  puVar2 = puRam0000000180878b48;
  if (param_1 == puRam0000000180878b48) {
    if (puRam0000000180878b48 == (undefined4 *)0x0) {
code_r0x00018074315d:
      if (param_2 == (undefined4 *)0x0) {
        return 2;
      }
      uStack_68 = *param_2;
      uStack_64 = param_2[1];
      uStack_60 = param_2[2];
      uStack_5c = param_2[3];
    }
    else {
      uVar3 = GetLastError();
      lVar6 = TlsGetValue(*puVar2);
      SetLastError(uVar3);
      if (lVar6 == 0) goto code_r0x00018074315d;
      uStack_68 = *(undefined4 *)(lVar6 + 0x10);
      uStack_64 = *(undefined4 *)(lVar6 + 0x14);
      uStack_60 = *(undefined4 *)(lVar6 + 0x18);
      uStack_5c = *(undefined4 *)(lVar6 + 0x1c);
    }
    lVar6 = CONCAT44(uStack_64,uStack_68);
  }
  else {
    plVar5 = (longlong *)FUN_180742fb0(&uStack_68);
    lVar6 = *plVar5;
    if (lVar6 == 0) {
      return 2;
    }
  }
  iVar4 = 0;
  if (param_1 == (undefined4 *)0x0) {
    return 0;
  }
  if (((lVar6 == 0) || (*(longlong *)(param_1 + 2) == 0)) || (param_2 == (undefined4 *)0x0))
  goto code_r0x00018074327a;
  FUN_180744620(param_1 + 4,&plStack_38);
  FUN_180744620(lVar6 + 0x30,&plStack_58);
  for (lVar1 = *(longlong *)(lVar6 + 0x58); lVar1 != 0; lVar1 = *(longlong *)(lVar1 + 0x10)) {
    if (*(undefined4 **)(lVar1 + 8) == param_1) goto code_r0x0001807431e0;
  }
  iVar4 = FUN_180745450(lVar6,param_1);
code_r0x0001807431e0:
  LOCK();
  UNLOCK();
  if (lStack_50 == 0) {
    LOCK();
    pplVar7 = (longlong **)*plStack_58;
    if (&plStack_58 == pplVar7) {
      *plStack_58 = 0;
      pplVar7 = &plStack_58;
    }
    UNLOCK();
    if (&plStack_58 != pplVar7) {
      FUN_1807445c0(auStack_40);
      LOCK();
      UNLOCK();
      goto code_r0x00018074321a;
    }
  }
  else {
code_r0x00018074321a:
    LOCK();
    lVar6 = *(longlong *)(lStack_50 + 0x10);
    bVar9 = lVar6 == 0;
    if (bVar9) {
      *(longlong *)(lStack_50 + 0x10) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (!bVar9) {
      SetEvent(lVar6);
    }
  }
  LOCK();
  UNLOCK();
  if (lStack_30 == 0) {
    LOCK();
    pplVar7 = (longlong **)*plStack_38;
    if (&plStack_38 == pplVar7) {
      *plStack_38 = 0;
      pplVar7 = &plStack_38;
    }
    UNLOCK();
    if (&plStack_38 != pplVar7) {
      FUN_1807445c0(auStack_20);
      LOCK();
      UNLOCK();
      goto code_r0x000180743263;
    }
  }
  else {
code_r0x000180743263:
    LOCK();
    lVar6 = *(longlong *)(lStack_30 + 0x10);
    bVar9 = lVar6 == 0;
    if (bVar9) {
      *(longlong *)(lStack_30 + 0x10) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (!bVar9) {
      SetEvent(lVar6);
    }
  }
  if (iVar4 != 0) {
    return iVar4;
  }
code_r0x00018074327a:
  iVar8 = 0;
  iVar4 = TlsSetValue(*param_1,param_2);
  if (iVar4 == 0) {
    iVar8 = 0xb;
  }
  return iVar8;
}

