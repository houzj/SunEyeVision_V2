
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_1801ce380(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  byte bVar1;
  byte bVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  undefined8 uVar12;
  undefined8 ****_Buf1;
  undefined1 *_Buf2;
  undefined8 ****ppppuVar13;
  bool bVar14;
  undefined1 auStack_d8 [32];
  undefined1 local_b8 [8];
  undefined8 local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  ulonglong local_98;
  ulonglong local_90;
  undefined8 ***local_88 [2];
  ulonglong local_78;
  ulonglong local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_b0 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(*param_1 + 0x3c) * 4)) {
  case 1:
    iVar3 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2);
    iVar4 = (**(code **)(*plVar7 + 0x80))(plVar7,param_3,*param_1);
    bVar14 = iVar3 < iVar4;
    break;
  case 2:
    lVar8 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2);
    lVar9 = (**(code **)(*plVar7 + 0x88))(plVar7,param_3,*param_1);
    bVar14 = lVar8 < lVar9;
    break;
  case 3:
    uVar6 = (**(code **)(*plVar7 + 0x90))(plVar7,param_2);
    uVar5 = (**(code **)(*plVar7 + 0x90))(plVar7,param_3,*param_1);
    bVar14 = uVar6 < uVar5;
    break;
  case 4:
    uVar10 = (**(code **)(*plVar7 + 0x98))(plVar7,param_2);
    uVar11 = (**(code **)(*plVar7 + 0x98))(plVar7,param_3,*param_1);
    bVar14 = uVar10 < uVar11;
    break;
  default:
    local_b8[0] = 0;
    uVar12 = FUN_180193b80(local_68,2,
                           "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                           0x683);
    uVar12 = FUN_180193d70(uVar12,"Invalid key for map field.");
    FUN_180193ca0(local_b8,uVar12);
    FUN_180193c40(local_68);
    bVar14 = true;
    break;
  case 7:
    bVar1 = (**(code **)(*plVar7 + 0xb0))(plVar7,param_2);
    bVar2 = (**(code **)(*plVar7 + 0xb0))(plVar7,param_3,*param_1);
    bVar14 = bVar1 < bVar2;
    break;
  case 9:
    (**(code **)(*plVar7 + 0xb8))(plVar7,local_88,param_2,*param_1);
    (**(code **)(*plVar7 + 0xb8))(plVar7,&local_a8,param_3,*param_1);
    uVar10 = local_70;
    ppppuVar13 = (undefined8 ****)local_88[0];
    _Buf2 = &local_a8;
    if (0xf < local_90) {
      _Buf2 = (undefined1 *)CONCAT71(uStack_a7,local_a8);
    }
    _Buf1 = local_88;
    if (0xf < local_70) {
      _Buf1 = (undefined8 ****)local_88[0];
    }
    uVar11 = local_98;
    if (local_78 < local_98) {
      uVar11 = local_78;
    }
    uVar6 = 0;
    if (uVar11 != 0) {
      uVar6 = memcmp(_Buf1,_Buf2,uVar11);
    }
    if (uVar6 == 0) {
      if (local_78 < local_98) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(local_78 != local_98);
      }
    }
    bVar14 = (int)uVar6 < 0;
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
      ppppuVar13 = (undefined8 ****)local_88[0];
      uVar10 = local_70;
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (0xf < uVar10) {
      operator_delete(ppppuVar13);
    }
  }
  return bVar14;
}

