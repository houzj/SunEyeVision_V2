// rea decompile_all
// name: HKR_COMM_CreateHandleEx
// address: 0x180002b50
// body: available
// range: 0x180002b50-0x180002d62 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 HKR_COMM_CreateHandleEx(undefined8 *param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined *puVar8;
  undefined4 uVar9;
  longlong lVar10;
  longlong *local_18;
  undefined4 local_10;
  
                    /* 0x2b50  333  HKR_COMM_CreateHandleEx */
  uVar3 = param_2[1] - 1;
  if (0x28 < uVar3) {
    return 0xe000000a;
  }
  lVar10 = (ulonglong)
           (&switchD_180002b95::switchdataD_180002d64)
           [(&switchD_180002b95::switchdataD_180002d7c)[(int)uVar3]] + 0x180000000;
  switch(param_2[1]) {
  case 1:
    uVar9 = 0;
    plVar5 = (longlong *)FUN_18000cd1c(8);
    if (plVar5 == (longlong *)0x0) {
LAB_180002cb2:
      plVar5 = (longlong *)0x0;
    }
    else {
      *plVar5 = (longlong)CHKR_FactoryCommunicationUdp::vftable;
    }
    break;
  default:
    goto switchD_180002b95_caseD_2;
  case 8:
  case 9:
  case 10:
  case 0xb:
  case 0xc:
    if ((DAT_18001d658 == 0) && (DAT_18001d850 != (code *)0x0)) {
      DAT_18001d658 = (*DAT_18001d850)();
    }
    uVar9 = 2;
    plVar5 = (longlong *)FUN_18000cd1c(0x18);
    if (plVar5 == (longlong *)0x0) goto LAB_180002cb2;
    *(undefined4 *)(plVar5 + 1) = param_2[1];
    lVar2 = DAT_18001d658;
    *plVar5 = (longlong)CHKR_FactoryCommunicationZeromq::vftable;
    plVar5[2] = lVar2;
    break;
  case 0x14:
  case 0x15:
  case 0x16:
  case 0x17:
  case 0x18:
  case 0x19:
  case 0x1a:
  case 0x1b:
    uVar9 = 1;
    plVar5 = (longlong *)FUN_18000cd1c(0x10);
    if (plVar5 == (longlong *)0x0) goto LAB_180002cb2;
    uVar1 = param_2[1];
    *plVar5 = (longlong)CHKR_FactoryCommunicationNanomsg::vftable;
    *(undefined4 *)(plVar5 + 1) = uVar1;
    break;
  case 0x1e:
  case 0x1f:
  case 0x20:
  case 0x21:
  case 0x22:
  case 0x23:
    uVar9 = 3;
    plVar5 = (longlong *)FUN_18000cd1c(0x10);
    if (plVar5 == (longlong *)0x0) goto LAB_180002cb2;
    uVar1 = param_2[1];
    *plVar5 = (longlong)CHKR_FactoryCommunicationHkrmq::vftable;
    *(undefined4 *)(plVar5 + 1) = uVar1;
    break;
  case 0x24:
  case 0x25:
  case 0x26:
  case 0x27:
  case 0x28:
  case 0x29:
    uVar9 = 4;
    plVar5 = (longlong *)FUN_18000cd1c(0x10);
    if (plVar5 == (longlong *)0x0) goto LAB_180002cb2;
    uVar1 = param_2[1];
    *(undefined4 *)((longlong)plVar5 + 0xc) = *param_2;
    *plVar5 = (longlong)CHKR_FactoryCommunicationPCIEMq::vftable;
    *(undefined4 *)(plVar5 + 1) = uVar1;
  }
  if (plVar5 != (longlong *)0x0) {
    plVar6 = (longlong *)(**(code **)(*plVar5 + 8))(plVar5);
    if (plVar6 != (longlong *)0x0) {
      (**(code **)*plVar5)(plVar5,1);
      uVar7 = (**(code **)(*plVar6 + 0x50))(plVar6);
      if ((int)uVar7 == 0) {
        puVar8 = &DAT_18001d870;
        *param_1 = plVar6;
        uVar3 = _Mtx_lock();
        if (uVar3 != 0) {
          puVar8 = (undefined *)(ulonglong)uVar3;
          std::_Throw_C_error(uVar3);
        }
        local_18 = plVar6;
        local_10 = uVar9;
        plVar5 = (longlong *)FUN_1800041e0(puVar8,&local_18);
        FUN_180004210((ulonglong)puVar8,&local_18,lVar10,(ulonglong *)(plVar5 + 4),plVar5);
        iVar4 = _Mtx_unlock(&DAT_18001d870);
        if (iVar4 != 0) {
          std::_Throw_C_error(iVar4);
        }
        return 0;
      }
      return uVar7;
    }
    (**(code **)*plVar5)();
  }
switchD_180002b95_caseD_2:
  return 0xe000000a;
}

