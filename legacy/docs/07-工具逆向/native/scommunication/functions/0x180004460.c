// rea decompile_all
// name: FUN_180004460
// address: 0x180004460
// body: available
// range: 0x180004460-0x180004729 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180004495 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180004460(undefined8 param_1,undefined8 *param_2,char param_3,longlong *param_4,
             undefined8 param_5,longlong *param_6)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  code *pcVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  
  if (0x555555555555553 < DAT_18001d868) {
    operator_delete(param_6);
    std::_Xlength_error("map/set<T> too long");
    pcVar4 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar4)();
    return puVar5;
  }
  DAT_18001d868 = DAT_18001d868 + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == DAT_18001d860) {
    DAT_18001d860[1] = (longlong)param_6;
    *DAT_18001d860 = (longlong)param_6;
  }
  else {
    if (param_3 != '\0') {
      *param_4 = (longlong)param_6;
      if (param_4 == (longlong *)*DAT_18001d860) {
        *DAT_18001d860 = (longlong)param_6;
      }
      goto LAB_1800044fa;
    }
    param_4[2] = (longlong)param_6;
    if (param_4 != (longlong *)DAT_18001d860[2]) goto LAB_1800044fa;
  }
  DAT_18001d860[2] = (longlong)param_6;
LAB_1800044fa:
  cVar1 = *(char *)(param_6[1] + 0x18);
  plVar6 = param_6;
  plVar7 = DAT_18001d860;
  do {
    DAT_18001d860 = plVar7;
    if (cVar1 != '\0') {
      *param_2 = param_6;
      *(undefined1 *)(plVar7[1] + 0x18) = 1;
      return param_2;
    }
    plVar7 = (longlong *)plVar6[1];
    plVar8 = *(longlong **)plVar7[1];
    if (plVar7 == plVar8) {
      lVar2 = ((longlong *)plVar7[1])[2];
      if (*(char *)(lVar2 + 0x18) == '\0') {
        *(undefined1 *)(plVar7 + 3) = 1;
        *(undefined1 *)(lVar2 + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar6 = *(longlong **)(plVar6[1] + 8);
      }
      else {
        if (plVar6 == (longlong *)plVar7[2]) {
          plVar6 = (longlong *)plVar7[2];
          plVar7[2] = *plVar6;
          if (*(char *)(*plVar6 + 0x19) == '\0') {
            *(longlong **)(*plVar6 + 8) = plVar7;
          }
          plVar6[1] = plVar7[1];
          if (plVar7 == (longlong *)DAT_18001d860[1]) {
            DAT_18001d860[1] = (longlong)plVar6;
          }
          else {
            plVar8 = (longlong *)plVar7[1];
            if (plVar7 == (longlong *)*plVar8) {
              *plVar8 = (longlong)plVar6;
            }
            else {
              plVar8[2] = (longlong)plVar6;
            }
          }
          *plVar6 = (longlong)plVar7;
          plVar7[1] = (longlong)plVar6;
          plVar6 = plVar7;
        }
        *(undefined1 *)(plVar6[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar6[1] + 8);
        plVar8 = (longlong *)*plVar7;
        *plVar7 = plVar8[2];
        if (*(char *)(plVar8[2] + 0x19) == '\0') {
          *(longlong **)(plVar8[2] + 8) = plVar7;
        }
        plVar8[1] = plVar7[1];
        if (plVar7 == (longlong *)DAT_18001d860[1]) {
          DAT_18001d860[1] = (longlong)plVar8;
          plVar8[2] = (longlong)plVar7;
        }
        else {
          plVar3 = (longlong *)plVar7[1];
          if (plVar7 == (longlong *)plVar3[2]) {
            plVar3[2] = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
          else {
            *plVar3 = (longlong)plVar8;
            plVar8[2] = (longlong)plVar7;
          }
        }
LAB_1800046fe:
        plVar7[1] = (longlong)plVar8;
      }
    }
    else {
      if ((char)plVar8[3] != '\0') {
        if (plVar6 == (longlong *)*plVar7) {
          lVar2 = *plVar7;
          *plVar7 = *(longlong *)(lVar2 + 0x10);
          if (*(char *)(*(longlong *)(lVar2 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar2 + 0x10) + 8) = plVar7;
          }
          *(longlong *)(lVar2 + 8) = plVar7[1];
          if (plVar7 == (longlong *)DAT_18001d860[1]) {
            DAT_18001d860[1] = lVar2;
          }
          else {
            plVar6 = (longlong *)plVar7[1];
            if (plVar7 == (longlong *)plVar6[2]) {
              plVar6[2] = lVar2;
            }
            else {
              *plVar6 = lVar2;
            }
          }
          *(longlong **)(lVar2 + 0x10) = plVar7;
          plVar7[1] = lVar2;
          plVar6 = plVar7;
        }
        *(undefined1 *)(plVar6[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar6[1] + 8);
        plVar8 = (longlong *)plVar7[2];
        plVar7[2] = *plVar8;
        if (*(char *)(*plVar8 + 0x19) == '\0') {
          *(longlong **)(*plVar8 + 8) = plVar7;
        }
        plVar8[1] = plVar7[1];
        if (plVar7 == (longlong *)DAT_18001d860[1]) {
          DAT_18001d860[1] = (longlong)plVar8;
        }
        else {
          puVar5 = (undefined8 *)plVar7[1];
          if (plVar7 == (longlong *)*puVar5) {
            *puVar5 = plVar8;
          }
          else {
            puVar5[2] = plVar8;
          }
        }
        *plVar8 = (longlong)plVar7;
        goto LAB_1800046fe;
      }
      *(undefined1 *)(plVar7 + 3) = 1;
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar6[1] + 8) + 0x18) = 0;
      plVar6 = *(longlong **)(plVar6[1] + 8);
    }
    cVar1 = *(char *)(plVar6[1] + 0x18);
    plVar7 = DAT_18001d860;
  } while( true );
}

