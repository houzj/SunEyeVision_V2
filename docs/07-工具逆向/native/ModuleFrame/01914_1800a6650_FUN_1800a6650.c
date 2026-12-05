
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800a6650(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar8;
  undefined1 auStack_4c8 [32];
  char *local_4a8;
  char *local_4a0;
  undefined4 *local_498;
  undefined8 *local_490;
  undefined4 local_488;
  undefined4 local_484;
  undefined8 local_480;
  undefined4 local_478;
  undefined1 local_474;
  undefined2 local_473;
  undefined1 local_471;
  undefined8 local_470;
  void *local_468 [3];
  ulonglong local_450;
  char local_448 [1024];
  ulonglong local_48;
  longlong lVar7;
  
  local_480 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_4c8;
  local_448[0] = '\0';
  memset(local_448 + 1,0,0x3ff);
  lVar6 = 0;
  local_484 = 0;
  local_478 = *(undefined4 *)(param_1 + 0x2c);
  local_474 = 0;
  local_473 = 0;
  local_471 = 0;
  local_470 = *(undefined8 *)(param_1 + 0xf8);
  local_488 = 0;
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  local_490 = (undefined8 *)&local_488;
  local_498 = &local_484;
  local_4a0 = (char *)CONCAT44(local_4a0._4_4_,0x400);
  local_4a8 = local_448;
  iVar3 = FUN_18011d850(&DAT_1802b3b2c,&local_478,"CmpSrcStr",0);
  if (iVar3 == 0) {
    lVar7 = lVar6;
    if (local_448[0] != '\0') {
      lVar8 = -1;
      do {
        lVar1 = lVar8 + 1;
        lVar7 = lVar8 + 1;
        lVar8 = lVar8 + 1;
      } while (local_448[lVar1] != '\0');
    }
    FUN_180006300(param_2,local_448,lVar7);
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_490 = (undefined8 *)&local_488;
    local_498 = &local_484;
    local_4a0 = (char *)CONCAT44(local_4a0._4_4_,0x400);
    local_4a8 = local_448;
    iVar3 = FUN_18011d850(&DAT_1802b3b2c,&local_478,"CmpDstStr",0);
    if (iVar3 == 0) {
      if (local_448[0] != '\0') {
        lVar7 = -1;
        do {
          lVar6 = lVar7 + 1;
          lVar8 = lVar7 + 1;
          lVar7 = lVar6;
        } while (local_448[lVar8] != '\0');
      }
      FUN_180006300(param_3,local_448,lVar6);
      return 0;
    }
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 == '\0') {
      return iVar3;
    }
    puVar4 = (undefined8 *)FUN_18008f870(local_468,iVar3);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar5 = FUN_18001db50();
    local_498 = (undefined4 *)CONCAT44(local_498._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_4a0 = "CmpDstStr";
    local_4a8 = (char *)CONCAT44(local_4a8._4_4_,0x498);
    local_490 = puVar4;
    FUN_180015b40(uVar5,4,
                  "[%s@%d] Get break dst compare value <%s> failed, loopId=%d, error code=%s",
                  "CGroupNode::GetBreakCmpStrValue");
  }
  else {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 == '\0') {
      return iVar3;
    }
    puVar4 = (undefined8 *)FUN_18008f870(local_468,iVar3);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar5 = FUN_18001db50();
    local_498 = (undefined4 *)CONCAT44(local_498._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_4a0 = "CmpSrcStr";
    local_4a8 = (char *)CONCAT44(local_4a8._4_4_,0x490);
    local_490 = puVar4;
    FUN_180015b40(uVar5,4,
                  "[%s@%d] Get break src compare value <%s> failed, loopId=%d, error code=%s",
                  "CGroupNode::GetBreakCmpStrValue");
  }
  if (0xf < local_450) {
    operator_delete(local_468[0]);
  }
  return iVar3;
}

