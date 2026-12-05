
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_18006c210(longlong param_1,undefined4 param_2,undefined1 *param_3)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  bool bVar4;
  char cVar5;
  int iVar6;
  DWORD DVar7;
  HANDLE pvVar8;
  longlong lVar9;
  longlong *plVar10;
  undefined8 uVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined1 auStack_178 [32];
  undefined4 local_158;
  DWORD local_150;
  longlong *local_148;
  longlong *local_140;
  longlong local_138;
  longlong *local_130;
  longlong *local_128;
  undefined8 local_120;
  longlong *local_118;
  longlong *local_110;
  longlong local_108 [3];
  longlong *local_f0;
  longlong local_e8;
  longlong *local_e0;
  undefined **local_d8;
  longlong local_d0;
  undefined ***local_c0;
  undefined1 local_b8 [24];
  undefined8 local_a0;
  undefined8 local_98;
  longlong local_88;
  int local_80;
  undefined4 local_7c;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  
  local_98 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  local_130 = (longlong *)CONCAT44(local_130._4_4_,param_2);
  local_118 = (longlong *)param_3;
  if (*(longlong *)(param_1 + 0x550) == 0) {
    pvVar8 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x550) = pvVar8;
  }
  if (*(longlong *)(param_1 + 0x548) == 0) {
    pvVar8 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x548) = pvVar8;
  }
  if ((*(longlong *)(param_1 + 0x550) == 0) || (*(longlong *)(param_1 + 0x548) == 0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      DVar7 = GetLastError();
      uVar11 = FUN_18001db50();
      local_158 = 0x1ecc;
      local_150 = DVar7;
      FUN_180015b40(uVar11,4,"[%s@%d] Create event object failed, sys error=%d",
                    "CControlDelegate::RunEachProcedureConfinuously");
    }
    return (longlong *)0xe0000002;
  }
  plVar12 = (longlong *)0x0;
  bVar4 = false;
  local_138 = 0;
  local_140 = (longlong *)FUN_18001f150();
  local_120 = 0;
  local_128 = (longlong *)FUN_18001f150();
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar6 = FUN_180115740(&DAT_1802b2890,&local_128);
  if (iVar6 == 0) {
    plVar10 = (longlong *)*local_128;
    plVar13 = plVar12;
    bVar4 = false;
    if (plVar10 != local_128) {
      do {
        plVar14 = local_140;
        plVar2 = (longlong *)plVar10[3];
        lVar3 = plVar10[2];
        if (plVar2 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar2 + 1) = (int)plVar2[1] + 1;
          UNLOCK();
        }
        local_e8 = lVar3;
        local_e0 = plVar2;
        if (((lVar3 == 0) || (*(int *)(lVar3 + 0x50) == 10999)) ||
           (*(int *)(lVar3 + 0x50) == 100000)) {
LAB_18006c37b:
          if (plVar2 != (longlong *)0x0) {
            LOCK();
            plVar14 = plVar2 + 1;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            if ((int)*plVar14 == 0) {
              (**(code **)*plVar2)(plVar2);
              LOCK();
              piVar1 = (int *)((longlong)plVar2 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar2 + 8))(plVar2);
              }
            }
          }
        }
        else {
          if (*(char *)(lVar3 + 0xe8) != '\0') {
            bVar4 = true;
            goto LAB_18006c37b;
          }
          local_148 = (longlong *)CONCAT44(local_148._4_4_,(int)plVar13 + 1);
          lVar9 = FUN_18001f260();
          if (local_138 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            break;
          }
          local_138 = local_138 + 1;
          plVar14[1] = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
          local_d8 = std::
                     _Func_impl<std::_Callable_obj<<lambda_8f4f3570c041dc8f4d341876ef523143>,0>,std::allocator<std::_Func_class<int>_>,int>
                     ::vftable;
          local_c0 = &local_d8;
          local_d0 = param_1;
          FUN_1800e2440(lVar3,&local_d8);
          if (plVar2 != (longlong *)0x0) {
            LOCK();
            plVar13 = plVar2 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plVar2)(plVar2);
              LOCK();
              piVar1 = (int *)((longlong)plVar2 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar2 + 8))(plVar2);
              }
            }
          }
          plVar13 = (longlong *)((ulonglong)local_148 & 0xffffffff);
        }
        plVar10 = (longlong *)*plVar10;
        plVar14 = plVar13;
      } while (plVar10 != local_128);
      if ((int)plVar14 != 0) {
        local_7c = local_130._0_4_;
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        local_88 = param_1;
        local_80 = (int)plVar14;
        FUN_180006470(&local_78,local_118,0,0xffffffffffffffff);
        FUN_18006e540(local_58,&local_140);
        local_118 = local_108;
        local_f0 = (longlong *)0x0;
        plVar10 = operator_new(0x50);
        if (plVar10 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        *plVar10 = (longlong)
                   std::
                   _Func_impl<std::_Callable_obj<<lambda_f76cb756490287b96ec3a6129350d4f4>,0>,std::allocator<std::_Func_class<int>_>,int>
                   ::vftable;
        local_110 = plVar10 + 1;
        *local_110 = local_88;
        *(int *)(plVar10 + 2) = local_80;
        *(undefined4 *)((longlong)plVar10 + 0x14) = local_7c;
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        local_148 = plVar10;
        local_130 = plVar10;
        FUN_180006470(plVar10 + 3,&local_78,0,0xffffffffffffffff);
        FUN_18006e540(plVar10 + 7,local_58);
        local_110 = local_108;
        local_f0 = plVar10;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_118 = (longlong *)local_b8;
        local_a0 = 0;
        FUN_1800f3f70(local_b8,local_108);
        FUN_1800fbd60(&DAT_1802b3998,local_b8);
        if (local_f0 != (longlong *)0x0) {
          (**(code **)(*local_f0 + 0x20))
                    (local_f0,CONCAT71((int7)((ulonglong)local_108 >> 8),local_f0 != local_108));
        }
        FUN_18001ee90(local_58);
        operator_delete(local_58[0]);
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        goto LAB_18006c630;
      }
    }
    param_2 = local_130._0_4_;
  }
  cVar5 = FUN_18001dbc0(4);
  if (cVar5 != '\0') {
    uVar11 = FUN_18001db50();
    local_158 = 0x1efb;
    local_150 = param_2;
    FUN_180015b40(uVar11,4,
                  "[%s@%d] Try to run procedure[%d] failed, there is no procedure can be run, maybe all disabled"
                  ,"CControlDelegate::RunEachProcedureConfinuously");
  }
  plVar12 = (longlong *)0xe0000316;
  if (bVar4) {
    plVar12 = (longlong *)0xe000031d;
  }
LAB_18006c630:
  plVar10 = (longlong *)*local_128;
  *local_128 = (longlong)local_128;
  local_128[1] = (longlong)local_128;
  if (plVar10 != local_128) {
    do {
      plVar13 = (longlong *)*plVar10;
      plVar2 = (longlong *)plVar10[3];
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar2 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      operator_delete(plVar10);
      plVar10 = plVar13;
    } while (plVar13 != local_128);
  }
  operator_delete(local_128);
  plVar10 = (longlong *)*local_140;
  *local_140 = (longlong)local_140;
  local_140[1] = (longlong)local_140;
  if (plVar10 != local_140) {
    do {
      plVar13 = (longlong *)*plVar10;
      plVar2 = (longlong *)plVar10[3];
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar2 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      operator_delete(plVar10);
      plVar10 = plVar13;
    } while (plVar13 != local_140);
  }
  operator_delete(local_140);
  return plVar12;
}

