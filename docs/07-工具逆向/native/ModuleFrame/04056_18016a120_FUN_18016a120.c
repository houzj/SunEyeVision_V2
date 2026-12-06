
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_18016a120(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [8];
  longlong local_80;
  longlong local_78;
  longlong local_70 [2];
  undefined1 local_60 [64];
  ulonglong local_20;
  
  local_70[1] = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  lVar1 = param_1 + 0x48;
  local_70[0] = param_2;
  FUN_1801940b0(lVar1);
  plVar2 = (longlong *)(param_1 + 0x50);
  FUN_1801ca8d0(plVar2,&local_78,local_70);
  if ((local_78 != *plVar2) && (lVar7 = *(longlong *)(local_78 + 0x18), lVar7 != 0)) {
    FUN_1801941b0(lVar1);
    return lVar7;
  }
  FUN_1801941b0(lVar1);
  lVar7 = *(longlong *)(*(longlong *)(param_2 + 0x10) + 0x10);
  lVar4 = FUN_180191c90();
  if (lVar7 == lVar4) {
    local_78 = **(undefined8 **)(param_2 + 0x10);
    if (0xf < *(ulonglong *)(local_78 + 0x18)) {
      local_78 = *(longlong *)local_78;
    }
    FUN_180191ed0(param_1 + 8,&local_80,&local_78);
    if ((local_80 != *(longlong *)(param_1 + 8)) &&
       (pcVar3 = *(code **)(local_80 + 0x18), pcVar3 != (code *)0x0)) {
      local_78 = lVar1;
      FUN_1801940b0(lVar1);
      FUN_1801ca8d0(plVar2,&local_80,local_70);
      if ((local_80 == *plVar2) || (lVar7 = *(longlong *)(local_80 + 0x18), lVar7 == 0)) {
        (*pcVar3)(**(undefined8 **)(param_2 + 0x10));
        FUN_1801ca8d0(plVar2,&local_80,local_70);
        if (local_80 == *plVar2) {
          lVar7 = 0;
        }
        else {
          lVar7 = *(longlong *)(local_80 + 0x18);
          if (lVar7 != 0) goto LAB_18016a2d6;
        }
        local_88[0] = 0;
        uVar5 = FUN_180193b80(local_60,2,
                              "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",
                              0x17f);
        uVar6 = *(undefined8 *)(param_2 + 8);
        uVar5 = FUN_180193d70(uVar5,"Type appears to be in generated pool but wasn\'t ");
        uVar5 = FUN_180193d70(uVar5,"registered: ");
        uVar6 = FUN_180193cb0(uVar5,uVar6);
        FUN_180193ca0(local_88,uVar6);
        FUN_180193c40(local_60);
      }
LAB_18016a2d6:
      FUN_1801941b0(lVar1);
      return lVar7;
    }
    local_88[0] = 0;
    uVar5 = FUN_180193b80(local_60,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x16e);
    uVar6 = **(undefined8 **)(param_2 + 0x10);
    uVar5 = FUN_180193d70(uVar5,"File appears to be in generated pool but wasn\'t registered: ");
    uVar6 = FUN_180193cb0(uVar5,uVar6);
    FUN_180193ca0(local_88,uVar6);
    FUN_180193c40(local_60);
  }
  return 0;
}

